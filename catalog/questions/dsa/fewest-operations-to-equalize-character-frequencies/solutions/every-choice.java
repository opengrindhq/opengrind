import java.util.Arrays;

class Solution {
    public int makeStringGood(String s) {
        int n = s.length();
        int[] counts = new int[26];
        for (int i = 0; i < n; i++) counts[s.charAt(i) - 'a']++;
        int[] present = new int[26];
        int k = 0;
        for (int letter = 0; letter < 26; letter++) {
            if (counts[letter] > 0) present[k++] = letter;
        }
        int best = n;
        for (int f = 1; f <= n; f++) {
            int[] costs = new int[(1 << k) - 1];
            // Bit i of choice says whether the i-th present letter is kept at f or cleared.
            for (int choice = 1; choice < (1 << k); choice++) {
                int cost = 0;
                int passed = 0; // how many the last letter can pass on
                for (int i = 0; i < k; i++) {
                    int count = counts[present[i]];
                    if (i > 0 && present[i - 1] != present[i] - 1) passed = 0; // not neighbours in the alphabet
                    if (((choice >> i) & 1) == 1) {
                        int shortBy = Math.max(0, f - count);
                        int extra = Math.max(0, count - f);
                        cost += extra + shortBy - Math.min(passed, shortBy);
                        passed = extra;
                    } else {
                        cost += count;
                        passed = count;
                    }
                }
                costs[choice - 1] = cost;
            }
            int cheapest = Arrays.stream(costs).min().getAsInt();
            best = Math.min(best, cheapest);
        }
        return best;
    }
}
