class Solution {
    public char dominantGrade(String grades) {
        int high = 0;
        char minHigh = 'Z', minLow = 'Z', minAll = 'Z';
        for (char g : grades.toCharArray()) {
            if (g < minAll) minAll = g;
            if (g <= 'C') {
                high++;
                if (g < minHigh) minHigh = g;
            } else if (g < minLow) {
                minLow = g;
            }
        }
        int low = grades.length() - high;
        if (high > low) return minHigh;
        if (low > high) return minLow;
        return minAll;
    }
}
