class Solution {
    public int closestTarget(String[] words, String target, int startIndex) {
        int n = words.length;
        int best = -1;
        for (int step : new int[] {1, -1}) {
            for (int moves = 0; moves < n; moves++) {
                int at = (startIndex + step * moves + n) % n;
                if (words[at].equals(target)) {
                    if (best == -1 || moves < best) {
                        best = moves;
                    }
                    break;
                }
            }
        }
        return best;
    }
}
