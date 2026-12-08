class Solution {
    public String topRatedTitle(String[] titles, int[] ratings) {
        String best = titles[0];
        int bestRating = ratings[0];
        for (int i = 1; i < titles.length; i++) {
            if (ratings[i] > bestRating || (ratings[i] == bestRating && titles[i].compareTo(best) < 0)) {
                best = titles[i];
                bestRating = ratings[i];
            }
        }
        return best;
    }
}
