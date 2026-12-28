import java.util.Arrays;

class Solution {
    public boolean[] canMakePalindromeQueries(String s, int[][] queries) {
        int n = s.length(), half = n / 2;
        boolean[] answers = new boolean[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int[] q = queries[j];
            // Position i is paired with position n - 1 - i, so both ranges become runs of pairs.
            int firstLo = q[0], firstHi = q[1] + 1;
            int secondLo = n - 1 - q[3], secondHi = n - q[2];
            // The letters each range holds and has not handed out yet.
            int[] firstSpare = new int[26], secondSpare = new int[26];
            for (int i = q[0]; i <= q[1]; i++) firstSpare[s.charAt(i) - 'a']++;
            for (int i = q[2]; i <= q[3]; i++) secondSpare[s.charAt(i) - 'a']++;
            boolean ok = true;
            for (int i = 0; i < half; i++) {
                char top = s.charAt(i), bottom = s.charAt(n - 1 - i);
                boolean inFirst = firstLo <= i && i < firstHi;
                boolean inSecond = secondLo <= i && i < secondHi;
                boolean shared = inFirst && inSecond;
                if (shared) continue;  // both letters can change, so nothing is decided here
                if (inFirst) {
                    firstSpare[bottom - 'a']--;  // bottom is fixed, so the first range must match it
                    ok = firstSpare[bottom - 'a'] >= 0;
                } else if (inSecond) {
                    secondSpare[top - 'a']--;
                    ok = secondSpare[top - 'a'] >= 0;
                } else {
                    ok = top == bottom;
                }
                if (!ok) break;
            }
            // What is left goes to the shared pairs, so both sides need the same letters.
            answers[j] = ok && Arrays.equals(firstSpare, secondSpare);
        }
        return answers;
    }
}
