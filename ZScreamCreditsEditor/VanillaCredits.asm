; $73038-$73C6C DATA
org $0EB038
{
    ; \task Data needs to be filled in or supplied with a binary file,
    ; etc. Seems to be text data for the credits sequence? ; Correct.

    ; Tile format:
    ; vhopppcc cccccccc
    ; These are all the actual tiles themselves, all characters and their available color variants.
    .tileData
    dw $38C7, $38C8, $38C9, $38CA, $38CB, $38CC, $38CD, $38CE
    dw $38CF, $38D7, $38D8, $38D9, $38DA, $38DB, $38DC, $38DD

    dw $38DE, $38DF, $38E0, $38E1, $38E2, $38E3, $38E4, $38F0
    dw $38F1, $38F2, $2CC7, $2CC8, $2CC9, $2CCA, $2CCB, $2CCC

    dw $2CCD, $2CCE, $2CCF, $2CD7, $2CD8, $2CD9, $2CDA, $2CDB
    dw $2CDC, $2CDD, $2CDE, $2CDF, $2CE0, $2CE1, $2CE2, $2CE3

    dw $2CE4, $2CF0, $2CF1, $2CF2, $2CE5, $2CF5, $2CF3, $2CF4
    dw $28C7, $28C8, $28C9, $28CA, $28CB, $28CC, $28CD, $28CE

    dw $28CF, $28D7, $28D8, $28D9, $28DA, $28DB, $28DC, $28DD
    dw $28DE, $28DF, $28E0, $28E1, $28E2, $28E3, $28E4, $28F0

    dw $28F1, $28F2, $28D6, $3CE6, $3CE7, $3CE8, $3CE9, $3CEA
    dw $3CEB, $3CEC, $3CED, $3CEE, $3CEF, $3C00, $3C01, $3C02

    dw $3C03, $3C04, $3C05, $3C06, $3C07, $3CAF, $3C09, $3C0A
    dw $3C0B, $3C0C, $3C0D, $3C0E, $3C0F, $3C20, $3C21, $3C22

    dw $3C23, $3C24, $3C25, $3C26, $3C27, $3C28, $3C29, $3CA1
    dw $3C6E, $3CF6, $3CF7, $3CF8, $3CF9, $3CFA, $3CFB, $3CFC

    dw $3CFD, $3CFE, $3CFF, $3C10, $3C11, $3C12, $3C13, $3C14
    dw $3C15, $3C16, $3C17, $3CBF, $3C19, $3C1A, $3C1B, $3C1C

    dw $3C1D, $3C1E, $3C1F, $3C30, $3C31, $3C32, $3C33, $3C34
    dw $3C35, $3C36, $3C37, $3C38, $3C39, $3CB1, $3C7E, $3CA9 

    warnpc $0EB178

    ; Line format:
    ; First byte: The number of blank tiles preceding the text.
    ; If 0xFF the whole line is blank.
    ; Second byte: The number of characters *2 -1.
    ; Third byte+: The characters themselves.

    ; $73178-$7393C DATA
    org $0EB178
    .LineData
    ST: ; ST short for start, makes the pointers not so messy below.

    Credit00:
    db $07, $23
    table CreditsSmallGreen.txt
    db "EXECUTIVE PRODUCER"

    ; Blank line
    BlankRow:
    db $FF

    Credit01:
    db $08, $1F
    table CreditsWhiteTop.txt
    db "HIROSHI YAMAUCHI"

    Credit02:
    db $08, $1F
    table CreditsWhiteBottom.txt
    db "HIROSHI YAMAUCHI"

    Credit03:
    db $0C, $0F
    table CreditsSmallYellow.txt
    db "PRODUCER"

    Credit04:
    db $08, $1F
    table CreditsWhiteTop.txt
    db "SHIGERU MIYAMOTO"

    Credit05:
    db $08, $1F
    table CreditsWhiteBottom.txt
    db "SHIGERU MIYAMOTO"

    Credit06:
    db $0C, $0F
    table CreditsSmallRed.txt
    db "DIRECTOR"

    Credit07:
    db $09, $1B
    table CreditsWhiteTop.txt
    db "TAKASHI TEZUKA"

    Credit08:
    db $09, $1B
    table CreditsWhiteBottom.txt
    db "TAKASHI TEZUKA"

    Credit09:
    db $09, $19
    table CreditsSmallGreen.txt
    db "SCRIPT WRITER"

    Credit0A:
    db $09, $1B
    table CreditsWhiteTop.txt
    db "KENSUKE TANABE"

    Credit0B:
    db $09, $1B
    table CreditsWhiteBottom.txt
    db "KENSUKE TANABE"

    Credit0C:
    db $06, $25
    table CreditsSmallYellow.txt
    db "ASSISTANT DIRECTORS"

    Credit0D:
    db $07, $21
    table CreditsWhiteTop.txt
    db "YASUHISA YAMAMURA"

    Credit0E:
    db $07, $21
    table CreditsWhiteBottom.txt
    db "YASUHISA YAMAMURA"

    Credit0F:
    db $09, $19
    table CreditsWhiteTop.txt
    db "YOICHI YAMADA"

    Credit10:
    db $09, $19
    table CreditsWhiteBottom.txt
    db "YOICHI YAMADA"

    Credit11:
    db $03, $31
    table CreditsSmallGreen.txt
    db "SCREEN GRAPHICS DESIGNERS"

    Credit12:
    db $08, $1F
    table CreditsSmallYellow.txt
    db "OBJECT DESIGNERS"

    Credit13:
    db $08, $1D
    table CreditsWhiteTop.txt
    db "SOICHIRO TOMITA"

    Credit14:
    db $08, $1D
    table CreditsWhiteBottom.txt
    db "SOICHIRO TOMITA"

    Credit15:
    db $09, $1B
    table CreditsWhiteTop.txt
    db "TAKAYA IMAMURA"

    Credit16:
    db $09, $1B
    table CreditsWhiteBottom.txt
    db "TAKAYA IMAMURA"

    Credit17:
    db $05, $29
    table CreditsSmallYellow.txt
    db "BACK GROUND DESIGNERS"

    Credit18:
    db $08, $1D
    table CreditsWhiteTop.txt
    db "MASANAO ARIMOTO"

    Credit19:
    db $08, $1D
    table CreditsWhiteBottom.txt
    db "MASANAO ARIMOTO"

    Credit1A:
    db $07, $21
    table CreditsWhiteTop.txt
    db "TSUYOSHI WATANABE"

    Credit1B:
    db $07, $21
    table CreditsWhiteBottom.txt
    db "TSUYOSHI WATANABE"

    Credit1C:
    db $08, $1F
    table CreditsSmallRed.txt
    db "PROGRAM DIRECTOR"

    Credit1D:
    db $08, $1F
    table CreditsWhiteTop.txt
    db "TOSHIHIKO NAKAGO"

    Credit1E:
    db $08, $1F
    table CreditsWhiteBottom.txt
    db "TOSHIHIKO NAKAGO"

    Credit1F:
    db $08, $1D
    table CreditsSmallGreen.txt
    db "MAIN PROGRAMMER"

    Credit20:
    db $08, $1F
    table CreditsWhiteTop.txt
    db "YASUNARI SOEJIMA"

    Credit21:
    db $08, $1F
    table CreditsWhiteBottom.txt
    db "YASUNARI SOEJIMA"

    Credit22:
    db $09, $1B
    table CreditsWhiteTop.txt
    db "KAZUAKI MORITA"

    Credit23:
    db $09, $1B
    table CreditsWhiteBottom.txt
    db "KAZUAKI MORITA"

    Credit24:
    db $0A, $15
    table CreditsSmallYellow.txt
    db "PROGRAMMERS"

    Credit25:
    db $08, $1F
    table CreditsWhiteTop.txt
    db "TATSUO NISHIYAMA"

    Credit26:
    db $08, $1F
    table CreditsWhiteBottom.txt
    db "TATSUO NISHIYAMA"

    Credit27:
    db $08, $1D
    table CreditsWhiteTop.txt
    db "YUICHI YAMAMOTO"

    Credit28:
    db $08, $1D
    table CreditsWhiteBottom.txt
    db "YUICHI YAMAMOTO"

    Credit29:
    db $08, $1F
    table CreditsWhiteTop.txt
    db "YOSHIHIRO NOMOTO"

    Credit2A:
    db $08, $1F
    table CreditsWhiteBottom.txt
    db "YOSHIHIRO NOMOTO"

    Credit2B:
    db $0B, $11
    table CreditsWhiteTop.txt
    db "EIJI NOTO"

    Credit2C:
    db $0B, $11
    table CreditsWhiteBottom.txt
    db "EIJI NOTO"

    Credit2D:
    db $08, $1D
    table CreditsWhiteTop.txt
    db "SATORU TAKAHATA"

    Credit2E:
    db $08, $1D
    table CreditsWhiteBottom.txt
    db "SATORU TAKAHATA"

    Credit2F:
    db $09, $1B
    table CreditsSmallRed.txt
    db "SOUND COMPOSER"

    Credit30:
    db $0B, $13
    table CreditsWhiteTop.txt
    db "KOJI KONDO"

    Credit31:
    db $0B, $13
    table CreditsWhiteBottom.txt
    db "KOJI KONDO"

    Credit32:
    db $0A, $17
    table CreditsSmallGreen.txt
    db "COORDINATORS"

    Credit33:
    db $0B, $13
    table CreditsWhiteTop.txt
    db "KEIZO KATO"

    Credit34:
    db $0B, $13
    table CreditsWhiteBottom.txt
    db "KEIZO KATO"

    Credit35:
    db $0A, $19
    table CreditsWhiteTop.txt
    db "TAKAO SHIMIZU"

    Credit36:
    db $0A, $19
    table CreditsWhiteBottom.txt
    db "TAKAO SHIMIZU"

    Credit37:
    db $08, $1F
    table CreditsSmallYellow.txt
    db "PRINTED ART WORK"

    Credit38:
    db $09, $19
    table CreditsWhiteTop.txt
    db "YOICHI KOTABE"

    Credit39:
    db $09, $19
    table CreditsWhiteBottom.txt
    db "YOICHI KOTABE"

    Credit3A:
    db $0A, $17
    table CreditsWhiteTop.txt
    db "HIDEKI FUJII"

    Credit3B:
    db $0A, $17
    table CreditsWhiteBottom.txt
    db "HIDEKI FUJII"

    Credit3C:
    db $08, $1F
    table CreditsWhiteTop.txt
    db "YOSHIAKI KOIZUMI"

    Credit3D:
    db $08, $1F
    table CreditsWhiteBottom.txt
    db "YOSHIAKI KOIZUMI"

    Credit3E:
    db $09, $1B
    table CreditsWhiteTop.txt
    db "YASUHIRO SAKAI"

    Credit3F:
    db $09, $1B
    table CreditsWhiteBottom.txt
    db "YASUHIRO SAKAI"

    Credit40:
    db $08, $1D
    table CreditsWhiteTop.txt
    db "TOMOAKI KUROUME"

    Credit41:
    db $08, $1D
    table CreditsWhiteBottom.txt
    db "TOMOAKI KUROUME"

    Credit42:
    db $07, $21
    table CreditsSmallRed.txt
    db "SPECIAL THANKS TO"

    Credit43:
    db $09, $19
    table CreditsWhiteTop.txt
    db "NOBUO OKAJIMA"

    Credit44:
    db $09, $19
    table CreditsWhiteBottom.txt
    db "NOBUO OKAJIMA"

    Credit45:
    db $07, $21
    table CreditsWhiteTop.txt
    db "YASUNORI TAKETANI"

    Credit46:
    db $07, $21
    table CreditsWhiteBottom.txt
    db "YASUNORI TAKETANI"

    Credit47:
    db $0A, $17
    table CreditsWhiteTop.txt
    db "KIYOSHI KODA"

    Credit48:
    db $0A, $17
    table CreditsWhiteBottom.txt
    db "KIYOSHI KODA"

    Credit49:
    db $07, $23
    table CreditsWhiteTop.txt
    db "TAKAMITSU KUZUHARA"

    Credit4A:
    db $07, $23
    table CreditsWhiteBottom.txt
    db "TAKAMITSU KUZUHARA"

    Credit4B:
    db $09, $1B
    table CreditsWhiteTop.txt
    db "HIRONOBU KAKUI"

    Credit4C:
    db $09, $1B
    table CreditsWhiteBottom.txt
    db "HIRONOBU KAKUI"

    Credit4D:
    db $07, $21
    table CreditsWhiteTop.txt
    db "SHIGEKI YAMASHIRO"

    Credit4E:
    db $07, $21
    table CreditsWhiteBottom.txt
    db "SHIGEKI YAMASHIRO"

    Credit4F:
    db $07, $21
    table CreditsSmallGreen.txt
    db "OBJECT PROGRAMMER"

    Credit50:
    db $09, $1B
    table CreditsWhiteTop.txt
    db "TOSHIO IWAWAKI"

    Credit51:
    db $09, $1B
    table CreditsWhiteBottom.txt
    db "TOSHIO IWAKAKI"

    Credit52:
    db $06, $25
    table CreditsWhiteTop.txt
    db "SHIGEHIRO KASAMATSU"

    Credit53:
    db $06, $25
    table CreditsWhiteBottom.txt
    db "SHIGEHIRO KASAMATSU"

    Credit54:
    db $0A, $19
    table CreditsWhiteTop.txt
    db "QUEST HISTORY"

    Credit55:
    db $0A, $19
    table CreditsWhiteBottom.txt
    db "QUEST HISTORY"

    Credit56:
    db $03, $33
    table CreditsSmallRed.txt
    db "LOCATION             GAMES"

    Credit57:
    db $04, $1F
    table CreditsSmallYellow.txt
    db "CASTLE OF HYRULE"

    Credit58:
    db $04, $1B
    table CreditsSmallGreen.txt
    db "CASTLE DUNGEON"

    Credit59:
    db $04, $15
    table CreditsSmallYellow.txt
    db "EAST PALACE"

    Credit5A:
    db $04, $19
    table CreditsSmallGreen.txt
    db "DESERT PALACE"

    Credit5B:
    db $04, $1B
    table CreditsSmallYellow.txt
    db "MOUNTAIN TOWER"

    Credit5C:
    db $08, $19
    table CreditsWhiteTop.txt
    db "1 DARK PALACE"

    Credit5D:
    db $03, $23
    table CreditsSmallRed.txt
    db "LEVEL"
    table CreditsWhiteBottom.txt
    db "1 DARK PALACE"

    Credit5E:
    db $08, $1B
    table CreditsWhiteTop.txt
    db "2 SWAMP PALACE"

    Credit5F:
    db $03, $25
    table CreditsSmallRed.txt
    db "LEVEL"
    table CreditsWhiteBottom.txt
    db "2 SWAMP PALACE"

    Credit60:
    db $08, $19
    table CreditsWhiteTop.txt
    db "3 SKULL WOODS"

    Credit61:
    db $03, $23
    table CreditsSmallRed.txt
    db "LEVEL"
    table CreditsWhiteBottom.txt
    db "3 SKULL WOODS"

    Credit62:
    db $08, $1B
    table CreditsWhiteTop.txt
    db "4 THIEVES'TOWN"

    Credit63:
    db $03, $25
    table CreditsSmallRed.txt
    db "LEVEL"
    table CreditsWhiteBottom.txt
    db "4 THIEVES'TOWN"

    Credit64:
    db $08, $17
    table CreditsWhiteTop.txt
    db "5 ICE PALACE"

    Credit65:
    db $03, $21
    table CreditsSmallRed.txt
    db "LEVEL"
    table CreditsWhiteBottom.txt
    db "5 ICE PALACE"

    Credit66:
    db $08, $19
    table CreditsWhiteTop.txt
    db "6 MISERY MIRE"

    Credit67:
    db $03, $23
    table CreditsSmallRed.txt
    db "LEVEL"
    table CreditsWhiteBottom.txt
    db "6 MISERY MIRE"

    Credit68:
    db $08, $19
    table CreditsWhiteTop.txt
    db "7 TURTLE ROCK"

    Credit69:
    db $03, $23
    table CreditsSmallRed.txt
    db "LEVEL"
    table CreditsWhiteBottom.txt
    db "7 TURTLE ROCK"

    Credit6A:
    db $08, $1D
    table CreditsWhiteTop.txt
    db "8 GANON's TOWER"

    Credit6B:
    db $03, $27
    table CreditsSmallRed.txt
    db "LEVEL"
    table CreditsWhiteBottom.txt
    db "8 GANON's TOWER"

    Credit6C:
    db $04, $23
    table CreditsWhiteTop.txt
    db "TOTAL GAMES PLAYED"

    Credit6D:
    db $04, $23
    table CreditsWhiteBottom.txt
    db "TOTAL GAMES PLAYED"

    Credit6E:
    db $08, $1F
    table CreditsWhiteTop.txt
    db "YASUNARI NISHIDA"

    Credit6F:
    db $08, $1F
    table CreditsWhiteBottom.txt
    db "YASUNARI NISHIDA"

    Credit70:
    db $05, $2B
    table CreditsSmallYellow.txt
    db "ENGLISH SCRIPT WRITERS"

    Credit71:
    db $0A, $17
    table CreditsWhiteTop.txt
    db "DANIEL OWSEN"

    Credit72:
    db $0A, $17
    table CreditsWhiteBottom.txt
    db "DANIEL OWSEN"

    Credit73:
    db $08, $1D
    table CreditsWhiteTop.txt
    db "HIROYUKI YAMADA"
    
    Credit74:
    db $08, $1D
    table CreditsWhiteBottom.txt
    db "HIROYUKI YAMADA"

    .linePointers
    dw #Credit00-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit01-#ST, #Credit02-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit03-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit04-#ST, #Credit05-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit06-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit07-#ST, #Credit08-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit09-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit0A-#ST, #Credit0B-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit0C-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit0D-#ST, #Credit0E-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit0F-#ST, #Credit10-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit11-#ST, #BlankRow-#ST, #Credit12-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit13-#ST, #Credit14-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit15-#ST, #Credit16-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit17-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit18-#ST, #Credit19-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit1A-#ST, #Credit1B-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit1V-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit1D-#ST, #Credit1E-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit1F-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit20-#ST, #Credit21-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit4F-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit22-#ST, #Credit23-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit24-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit25-#ST, #Credit26-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit27-#ST, #Credit28-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit29-#ST, #Credit2A-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit2B-#ST, #Credit2C-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit2D-#ST, #Credit2E-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit50-#ST, #Credit51-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit52-#ST, #Credit53-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit6E-#ST, #Credit6F-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit2F-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit30-#ST, #Credit31-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit32-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit33-#ST, #Credit34-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit35-#ST, #Credit36-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit37-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit38-#ST, #Credit39-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit3A-#ST, #Credit3B-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit3C-#ST, #Credit3D-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit3E-#ST, #Credit3F-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit40-#ST, #Credit41-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit70-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit71-#ST, #Credit72-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit73-#ST, #Credit74-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit42-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit43-#ST, #Credit44-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit45-#ST, #Credit46-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit47-#ST, #Credit48-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit49-#ST, #Credit4A-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit4B-#ST, #Credit4C-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit4D-#ST, #Credit4E-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #Credit54-#ST, #Credit55-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit56-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #Credit57-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit58-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #Credit59-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit5A-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #Credit5B-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit5C-#ST, #Credit5D-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #Credit5E-#ST, #Credit5F-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit60-#ST, #Credit61-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #Credit62-#ST, #Credit63-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit64-#ST, #Credit65-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #Credit66-#ST, #Credit67-#ST, #BlankRow-#ST, #BlankRow-#ST, #Credit68-#ST, #Credit69-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #Credit6A-#ST, #Credit6B-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST, #BlankRow-#ST
    dw #Credit6C-#ST, #Credit6D-#ST
}