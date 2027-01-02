class Solution {
    public String topRatedTitle(String[] titles, int[] ratings) {
        String bestTitle = titles[0];
        int bestRating = ratings[0];
        for (int i = 1; i < titles.length; i++) {
            if (ratings[i] > bestRating || (ratings[i] == bestRating && titles[i].compareTo(bestTitle) < 0)) {
                bestTitle = titles[i];
                bestRating = ratings[i];
            }
        }
        return bestTitle;
    }
}
