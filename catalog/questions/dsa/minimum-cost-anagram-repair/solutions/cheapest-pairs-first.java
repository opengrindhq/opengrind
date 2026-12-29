import java.util.Arrays;

class Solution {
    private boolean isVowel(char letter) {
        return "aeiou".indexOf(letter) >= 0;
    }

    public int minRepairCost(String s, String t) {
        int n = s.length();
        boolean[] sVowel = new boolean[n];
        boolean[] tVowel = new boolean[n];
        for (int i = 0; i < n; i++) {
            sVowel[i] = isVowel(s.charAt(i));
            tVowel[i] = isVowel(t.charAt(i));
        }
        char[] repaired = s.toCharArray();
        int[] cost = new int[n];  // cost[i]: what replacing s[i] costs, -1 while it waits for a partner
        Arrays.fill(cost, -1);
        boolean[] used = new boolean[n];  // used[j]: a letter of s already turns into t[j]
        int total = 0;
        for (int price = 0; price < 3; price++) {  // equal letters, then a vowel with a consonant, then the rest
            for (int i = 0; i < n; i++) {
                if (cost[i] != -1) continue;
                int partner = -1;
                for (int j = 0; j < n; j++) {
                    if (used[j]) continue;
                    int pairCost = s.charAt(i) == t.charAt(j) ? 0 : sVowel[i] != tVowel[j] ? 1 : 2;
                    if (pairCost == price) {
                        partner = j;
                        break;
                    }
                }
                if (partner >= 0) {
                    used[partner] = true;
                    repaired[i] = t.charAt(partner);
                    cost[i] = price;
                    total += price;
                }
            }
        }
        return total;
    }
}
