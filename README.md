# GenSteamAchievementL10n
生成Steam成就的多语言文件

# 输入文本（制表符分隔）
steamKey	english	dutch	finnish	french \
key	English	Dutch	Finnish	French \
说明	英语	荷兰语	芬兰语	法语 \
NEW_ACHIEVEMENT_5_0_NAME	Unyielding will	Onverzettelijke wil	Peräänantamaton tahto	Une volonté inflexible \
NEW_ACHIEVEMENT_5_0_DESC	Win a battle with less than 10% HP	Win een gevecht met minder dan 10% HP	Voita taistelu alle 10 % HP:llä	Gagnez une bataille avec moins de 10 % de PV \
NEW_ACHIEVEMENT_5_1_NAME	Brave and good at fighting	Dapper en goed in vechten	Rohkea ja hyvä taistelemaan	Brave et bon combattant \
NEW_ACHIEVEMENT_5_1_DESC	Win 50 battles	Win 50 gevechten	Voita 50 taistelua	Gagnez 50 batailles \
NEW_ACHIEVEMENT_5_2_NAME	Gritty	Stenig	Hiekkainen	Graveleux \
NEW_ACHIEVEMENT_5_2_DESC	Reach 30 deaths	Bereik 30 doden	Saavuta 30 kuolemaa	Atteindre 30 morts \
NEW_ACHIEVEMENT_5_3_NAME	Sandra	Sandra	Sandra	Sandra \
NEW_ACHIEVEMENT_5_3_DESC	Sandra joins the team	Sandra versterkt het team	Sandra liittyy tiimiin	Sandra rejoint l’équipe \
NEW_ACHIEVEMENT_5_4_NAME	Maeve	Maeve	Maeve	Maeve \
NEW_ACHIEVEMENT_5_4_DESC	Maeve joins the team	Maeve komt het team versterken	Maeve liittyy tiimiin	Maeve rejoint l’équipe \
NEW_ACHIEVEMENT_5_5_NAME	Annie	Annie	Annie	Annie \
NEW_ACHIEVEMENT_5_5_DESC	Annie joins the team	Annie wordt teamlid	Annie liittyy tiimiin	Annie se joint à l’équipe \
NEW_ACHIEVEMENT_5_6_NAME	Hilda	Hilda	Hilda	Hilda \

|steamKey|english|dutch|finnish|french|
| ----- | ------ | ------ | ------ | ------ |
|key|English|Dutch|Finnish|French|
|说明|英语|荷兰语|芬兰语|法语|
|KEY|V1|V2|V2|V3|
|KEY|V1|V2|V2|V3|
|KEY|V1|V2|V2|V3|
|KEY|V1|V2|V2|V3|

第1行是steam的多语言key，第2行和第3行都是注释，第4行开始是值。

#输出
```
"lang"{
	"english"
	{
		"Tokens"
		{
			"NEW_ACHIEVEMENT_5_0_NAME"	"Unyielding will"
			"NEW_ACHIEVEMENT_5_0_DESC"	"Win a battle with less than 10% HP"
			"NEW_ACHIEVEMENT_5_1_NAME"	"Brave and good at fighting"
			"NEW_ACHIEVEMENT_5_1_DESC"	"Win 50 battles"
			"NEW_ACHIEVEMENT_5_2_NAME"	"Gritty"
		}
	}
	"dutch"
	{
		"Tokens"
		{
			"NEW_ACHIEVEMENT_5_0_NAME"	"Onverzettelijke wil"
			"NEW_ACHIEVEMENT_5_0_DESC"	"Win een gevecht met minder dan 10% HP"
			"NEW_ACHIEVEMENT_5_1_NAME"	"Dapper en goed in vechten"
			"NEW_ACHIEVEMENT_5_1_DESC"	"Win 50 gevechten"
			"NEW_ACHIEVEMENT_5_2_NAME"	"Stenig"
			"NEW_ACHIEVEMENT_5_2_DESC"	"Bereik 30 doden"
			"NEW_ACHIEVEMENT_5_3_NAME"	"Sandra"
			"NEW_ACHIEVEMENT_5_3_DESC"	"Sandra versterkt het team"
		}
	}
	"finnish"
	{
		"Tokens"
		{
			"NEW_ACHIEVEMENT_5_0_NAME"	"Peräänantamaton tahto"
			"NEW_ACHIEVEMENT_5_0_DESC"	"Voita taistelu alle 10 % HP:llä"
			"NEW_ACHIEVEMENT_5_1_NAME"	"Rohkea ja hyvä taistelemaan"
			"NEW_ACHIEVEMENT_5_1_DESC"	"Voita 50 taistelua"
			"NEW_ACHIEVEMENT_5_2_NAME"	"Hiekkainen"
			"NEW_ACHIEVEMENT_5_2_DESC"	"Saavuta 30 kuolemaa"
		}
	}
	"french"
	{
		"Tokens"
		{
			"NEW_ACHIEVEMENT_5_0_NAME"	"Une volonté inflexible"
			"NEW_ACHIEVEMENT_5_0_DESC"	"Gagnez une bataille avec moins de 10 % de PV"
			"NEW_ACHIEVEMENT_5_1_NAME"	"Brave et bon combattant"
			"NEW_ACHIEVEMENT_5_1_DESC"	"Gagnez 50 batailles"
			"NEW_ACHIEVEMENT_5_2_NAME"	"Graveleux"
			"NEW_ACHIEVEMENT_5_2_DESC"	"Atteindre 30 morts"
			"NEW_ACHIEVEMENT_5_3_NAME"	"Sandra"
			"NEW_ACHIEVEMENT_5_3_DESC"	"Sandra rejoint l’équipe"
		}
	}
}
```
