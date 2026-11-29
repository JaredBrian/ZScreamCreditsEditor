using System;

namespace ZCompressLibrary
{
    internal class compression_piece
    {
        public byte Command;
        public int Length;
        public byte[] Argument;
        public int ArgumentLength;
        public compression_piece Next;

        public compression_piece(byte command, int length, byte[] args, int argument_length)
        {
            this.Command = command;
            this.Length = length;
            this.Argument = new byte[argument_length];
            Array.Copy(args, this.Argument, argument_length);
            this.ArgumentLength = argument_length;
            this.Next = null;
        }

        public static compression_piece merge_copy(compression_piece start)
        {
            compression_piece piece = start;
            while (piece != null)
            {
                if (piece.Command == Common.D_CMD_COPY && piece.Next != null && piece.Next.Command == Common.D_CMD_COPY)
                {
                    if (piece.Length + piece.Next.Length < Common.D_MAX_LENGTH)
                    {
                        int previous_length = piece.Length;
                        piece.Length += piece.Next.Length;
                        Array.Resize(ref piece.Argument, piece.Length);
                        piece.ArgumentLength = piece.Length;
                        Array.Copy(piece.Next.Argument, 0, piece.Argument, previous_length, piece.Next.ArgumentLength);
                        piece.Next = piece.Next.Next;
                        continue;
                    }
                }

                piece = piece.Next;
            }

            return start;
        }
    }
}
