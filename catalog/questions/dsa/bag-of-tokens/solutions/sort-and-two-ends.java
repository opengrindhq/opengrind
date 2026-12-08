class Solution {
    public int bagOfTokensScore(int[] tokens, int power) {
        int[] sorted = tokens.clone();
        Arrays.sort(sorted);
        int low = 0, high = sorted.length - 1;
        int score = 0, best = 0;
        while (low <= high) {
            if (power >= sorted[low]) {
                power -= sorted[low];
                low++;
                score++;
                best = Math.max(best, score);
            } else if (score > 0 && low < high) {
                power += sorted[high];
                high--;
                score--;
            } else {
                break;
            }
        }
        return best;
    }
}
