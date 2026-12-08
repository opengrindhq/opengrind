class Solution {
    public int minSwaps(String s) {
        int n = s.length();
        int ones = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '1') ones++;
        }
        int best = -1;
        for (char first : new char[]{'0', '1'}) {
            // The alternating string of this length that starts with `first`.
            char[] target = new char[n];
            int targetOnes = 0;
            for (int i = 0; i < n; i++) {
                if (i % 2 == 0) {
                    target[i] = first;
                } else {
                    target[i] = (first == '0') ? '1' : '0';
                }
                if (target[i] == '1') targetOnes++;
            }
            if (targetOnes != ones) continue;
            // A swap can fix a one that sits on a zero spot and a zero on a one spot together.
            int misplacedOnes = 0;
            for (int i = 0; i < n; i++) {
                if (s.charAt(i) == '1' && target[i] == '0') misplacedOnes++;
            }
            if (best < 0 || misplacedOnes < best) best = misplacedOnes;
        }
        return best;
    }
}
