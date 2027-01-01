class Solution {
    public long countTriples(String[] strings) {
        String letters = "cakes";
        long[] counts = new long[5];
        for (String name : strings) {
            if (name.isEmpty()) continue;
            int pos = letters.indexOf(name.charAt(0));
            if (pos >= 0) counts[pos]++;
        }
        long total = 0;
        for (int i = 0; i < 5; i++)
            for (int j = i + 1; j < 5; j++)
                for (int k = j + 1; k < 5; k++) {
                    long ways = counts[i] * counts[j] * counts[k];
                    total += ways;
                }
        return total;
    }
}
