class Solution {
    public String categoryHighestAverage(String[] categories, int[] values) {
        String best = "";
        long bestTotal = 0, bestCount = 0;
        for (String name : categories) {
            long total = 0, count = 0;
            for (int j = 0; j < categories.length; j++) {
                if (categories[j].equals(name)) {
                    total += values[j];
                    count += 1;
                }
            }
            // total / count > bestTotal / bestCount, without dividing
            long mine = total * bestCount;
            long theirs = bestTotal * count;
            if (bestCount == 0 || mine > theirs) {
                best = name;
                bestTotal = total;
                bestCount = count;
            }
        }
        return best;
    }
}
