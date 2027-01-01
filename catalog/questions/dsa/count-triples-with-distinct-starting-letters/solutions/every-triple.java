class Solution {
    public long countTriples(String[] strings) {
        int n = strings.length;
        long total = 0;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                for (int k = j + 1; k < n; k++) {
                    char first = firstOf(strings[i]), second = firstOf(strings[j]), third = firstOf(strings[k]);
                    boolean different = first != second && first != third && second != third;
                    boolean fits = different && allowed(first) && allowed(second) && allowed(third);
                    if (fits) total++;
                }
        return total;
    }

    // An empty name gives '-', which is not one of the letters.
    private char firstOf(String name) {
        return name.isEmpty() ? '-' : name.charAt(0);
    }

    private boolean allowed(char c) {
        return "cakes".indexOf(c) >= 0;
    }
}
