class Solution {
    public boolean[] canMakePalindromeQueries(String s, int[][] queries) {
        int n = s.length(), half = n / 2;
        // Position i of the first half is paired with position n - 1 - i of the second half.
        // left[k]: how often each letter is in the first k pairs, first half; right[k]: the same for their partners.
        int[][] left = new int[half + 1][26];
        int[][] right = new int[half + 1][26];
        int[] bad = new int[half + 1];  // bad[k]: mismatched pairs among the first k
        for (int i = 0; i < half; i++) {
            char top = s.charAt(i), bottom = s.charAt(n - 1 - i);
            left[i + 1] = left[i].clone();
            left[i + 1][top - 'a']++;
            right[i + 1] = right[i].clone();
            right[i + 1][bottom - 'a']++;
            bad[i + 1] = bad[i] + (top != bottom ? 1 : 0);
        }

        boolean[] answers = new boolean[queries.length];
        for (int j = 0; j < queries.length; j++) {
            int[] q = queries[j];
            int firstLo = q[0], firstHi = q[1] + 1;
            int secondLo = n - 1 - q[3], secondHi = n - q[2];  // the second range, as pairs
            int bothLo = Math.max(firstLo, secondLo);
            int bothHi = Math.max(bothLo, Math.min(firstHi, secondHi));  // equal to bothLo when no pair is shared

            // Pairs that no range touches must already match.
            int firstBad = bad[firstHi] - bad[firstLo];
            int secondBad = bad[secondHi] - bad[secondLo];
            int inReach = firstBad + secondBad - (bad[bothHi] - bad[bothLo]);
            if (inReach != bad[half]) {
                answers[j] = false;
                continue;
            }

            // What each range holds, minus what it owes to the pairs only it touches.
            boolean ok = true;
            for (int k = 0; k < 26 && ok; k++) {
                int firstHas = left[firstHi][k] - left[firstLo][k];
                int firstOwes = right[firstHi][k] - right[firstLo][k] - (right[bothHi][k] - right[bothLo][k]);
                int firstSpare = firstHas - firstOwes;
                int secondHas = right[secondHi][k] - right[secondLo][k];
                int secondOwes = left[secondHi][k] - left[secondLo][k] - (left[bothHi][k] - left[bothLo][k]);
                int secondSpare = secondHas - secondOwes;
                // A count below zero means a range owes a letter it does not hold.
                ok = firstSpare == secondSpare && firstSpare >= 0;
            }
            answers[j] = ok;
        }
        return answers;
    }
}
