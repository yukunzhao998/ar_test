using System.Collections.Generic;

public static class QuizMetaBank
{
    public class QuestionMeta
    {
        public string questionKey;
        public string explanationKey;
        public string[] optionKeys;       // A,B,C,D,(E)
        public int[] correctIndexes;      // 0=A,1=B,2=C,3=D,4=E
        public int requiredSelections;    // 单选=1，多选=2
    }

    public class AnimalQuizMeta
    {
        public string animalNameKey;
        public QuestionMeta[] questions;
    }

    // 注意：顺序必须和 Individual.cs 的 animalList 一致
    // 0 mudskipper, 1 crab, 2 frog, 3 owl, 4 bird
    public static readonly AnimalQuizMeta[] Data = new AnimalQuizMeta[]
    {
        // 0 - Great Blue Mudskipper / 大彈塗魚
        new AnimalQuizMeta
        {
            animalNameKey = "animal_name_0",
            questions = new QuestionMeta[]
            {
                new QuestionMeta
                {
                    questionKey = "quiz_q_0_0",
                    explanationKey = "quiz_exp_0_0",
                    optionKeys = new string[]
                    {
                        "quiz_opt_0_0_A",
                        "quiz_opt_0_0_B",
                        "quiz_opt_0_0_C",
                        "quiz_opt_0_0_D",
                        "quiz_opt_0_0_E"
                    },
                    correctIndexes = new int[] { 4 },   // E
                    requiredSelections = 1
                },
                new QuestionMeta
                {
                    questionKey = "quiz_q_0_1",
                    explanationKey = "quiz_exp_0_1",
                    optionKeys = new string[]
                    {
                        "quiz_opt_0_1_A",
                        "quiz_opt_0_1_B",
                        "quiz_opt_0_1_C",
                        "quiz_opt_0_1_D"
                    },
                    correctIndexes = new int[] { 1, 3 }, // B, D
                    requiredSelections = 2
                }
            }
        },

        // 1 - Splendid Fiddler Crab / 麗彩擬瘦招潮蟹
        new AnimalQuizMeta
        {
            animalNameKey = "animal_name_1",
            questions = new QuestionMeta[]
            {
                new QuestionMeta
                {
                    questionKey = "quiz_q_1_0",
                    explanationKey = "quiz_exp_1_0",
                    optionKeys = new string[]
                    {
                        "quiz_opt_1_0_A",
                        "quiz_opt_1_0_B",
                        "quiz_opt_1_0_C",
                        "quiz_opt_1_0_D"
                    },
                    correctIndexes = new int[] { 3 },   // D
                    requiredSelections = 1
                },
                new QuestionMeta
                {
                    questionKey = "quiz_q_1_1",
                    explanationKey = "quiz_exp_1_1",
                    optionKeys = new string[]
                    {
                        "quiz_opt_1_1_A",
                        "quiz_opt_1_1_B",
                        "quiz_opt_1_1_C"
                    },
                    correctIndexes = new int[] { 1 },   // B
                    requiredSelections = 1
                }
            }
        },

        // 2 - Chinese Bullfrog / 虎紋蛙
        new AnimalQuizMeta
        {
            animalNameKey = "animal_name_2",
            questions = new QuestionMeta[]
            {
                new QuestionMeta
                {
                    questionKey = "quiz_q_2_0",
                    explanationKey = "quiz_exp_2_0",
                    optionKeys = new string[]
                    {
                        "quiz_opt_2_0_A",
                        "quiz_opt_2_0_B",
                        "quiz_opt_2_0_C"
                    },
                    correctIndexes = new int[] { 1 },   // B
                    requiredSelections = 1
                },
                new QuestionMeta
                {
                    questionKey = "quiz_q_2_1",
                    explanationKey = "quiz_exp_2_1",
                    optionKeys = new string[]
                    {
                        "quiz_opt_2_1_A",
                        "quiz_opt_2_1_B",
                        "quiz_opt_2_1_C",
                        "quiz_opt_2_1_D"
                    },
                    correctIndexes = new int[] { 0, 1 }, // A, B
                    requiredSelections = 2
                }
            }
        },

        // 3 - Collared Scops Owl / 領角鴞
        new AnimalQuizMeta
        {
            animalNameKey = "animal_name_3",
            questions = new QuestionMeta[]
            {
                new QuestionMeta
                {
                    questionKey = "quiz_q_3_0",
                    explanationKey = "quiz_exp_3_0",
                    optionKeys = new string[]
                    {
                        "quiz_opt_3_0_A",
                        "quiz_opt_3_0_B",
                        "quiz_opt_3_0_C",
                        "quiz_opt_3_0_D"
                    },
                    correctIndexes = new int[] { 3 },   // D
                    requiredSelections = 1
                },
                new QuestionMeta
                {
                    questionKey = "quiz_q_3_1",
                    explanationKey = "quiz_exp_3_1",
                    optionKeys = new string[]
                    {
                        "quiz_opt_3_1_A",
                        "quiz_opt_3_1_B",
                        "quiz_opt_3_1_C",
                        "quiz_opt_3_1_D"
                    },
                    correctIndexes = new int[] { 0 },   // A
                    requiredSelections = 1
                }
            }
        },

        // 4 - Black-Capped Kingfisher / 藍翡翠
        new AnimalQuizMeta
        {
            animalNameKey = "animal_name_4",
            questions = new QuestionMeta[]
            {
                new QuestionMeta
                {
                    questionKey = "quiz_q_4_0",
                    explanationKey = "quiz_exp_4_0",
                    optionKeys = new string[]
                    {
                        "quiz_opt_4_0_A",
                        "quiz_opt_4_0_B",
                        "quiz_opt_4_0_C",
                        "quiz_opt_4_0_D"
                    },
                    correctIndexes = new int[] { 1 },   // B
                    requiredSelections = 1
                },
                new QuestionMeta
                {
                    questionKey = "quiz_q_4_1",
                    explanationKey = "quiz_exp_4_1",
                    optionKeys = new string[]
                    {
                        "quiz_opt_4_1_A",
                        "quiz_opt_4_1_B",
                        "quiz_opt_4_1_C",
                        "quiz_opt_4_1_D"
                    },
                    correctIndexes = new int[] { 0, 1 }, // A, B
                    requiredSelections = 2
                }
            }
        }
    };

    public static string GetAnswerKey(int animalId, int questionIndex)
    {
        return $"quiz_answer_{animalId}_{questionIndex}";
    }

    public static string GetScoreKey(int animalId)
    {
        return $"quiz_score_{animalId}";
    }

    public static string OptionIndexToLetter(int index)
    {
        switch (index)
        {
            case 0: return "A";
            case 1: return "B";
            case 2: return "C";
            case 3: return "D";
            case 4: return "E";
            default: return "?";
        }
    }

    public static string CorrectAnswerToString(int[] indexes)
    {
        List<int> list = new List<int>(indexes);
        list.Sort();

        string result = "";
        for (int i = 0; i < list.Count; i++)
        {
            result += OptionIndexToLetter(list[i]);
            if (i < list.Count - 1)
                result += ", ";
        }
        return result;
    }
}