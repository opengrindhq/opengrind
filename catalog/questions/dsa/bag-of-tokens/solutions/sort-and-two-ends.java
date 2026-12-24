class Solution {
    public int bagOfTokensScore(int[] tokens, int power) {
        int[] ordered = tokens.clone();
        Arrays.sort(ordered);
        int low = 0, high = ordered.length - 1;
        int score = 0, best = 0;
        while (low <= high) {
            int cheapest = ordered[low], dearest = ordered[high];
            if (power >= cheapest) {
                power -= cheapest;
                low++;
                score++;
                best = Math.max(best, score);
            } else if (score > 0 && low < high) {
                // dearest is at least cheapest, so the next pass buys this point back.
                power += dearest;
                high--;
                score--;
            } else {
                break;
            }
        }
        return best;
    }
}
