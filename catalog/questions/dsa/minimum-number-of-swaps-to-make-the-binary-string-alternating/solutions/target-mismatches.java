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
            char other = (first == '0') ? '1' : '0';
            char[] target = new char[n];
            int targetOnes = 0;
            for (int i = 0; i < n; i++) {
                target[i] = (i % 2 == 0) ? first : other;
                if (target[i] == '1') targetOnes++;
            }
            int misplacedOnes = 0;
            // A swap never changes how many ones there are, so this form is out of reach.
            if (targetOnes != ones) continue;
            // Every misplaced one trades with its own misplaced zero, so counting the ones is enough.
            for (int i = 0; i < n; i++) {
                if (s.charAt(i) == '1' && target[i] == '0') misplacedOnes++;
            }
            if (best < 0 || misplacedOnes < best) best = misplacedOnes;
        }
        return best;
    }
}
