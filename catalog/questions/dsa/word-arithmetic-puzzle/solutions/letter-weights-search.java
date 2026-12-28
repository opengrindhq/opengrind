class Solution {
    public boolean isSolvable(String[] words, String result) {
        Map<Character, Long> weight = new HashMap<>();
        Set<Character> leadingLetters = new HashSet<>();
        for (String word : words) {
            if (word.length() > 1) leadingLetters.add(word.charAt(0));
            long place = 1;
            for (int k = word.length() - 1; k >= 0; k--) {
                weight.merge(word.charAt(k), place, Long::sum);
                place *= 10;
            }
        }
        if (result.length() > 1) leadingLetters.add(result.charAt(0));
        long unit = 1;
        for (int k = result.length() - 1; k >= 0; k--) {
            weight.merge(result.charAt(k), -unit, Long::sum);
            unit *= 10;
        }
        List<Character> letters = new ArrayList<>(weight.keySet());
        letters.sort((a, b) -> Long.compare(Math.abs(weight.get(b)), Math.abs(weight.get(a))));
        if (letters.size() > 10) return false;
        int n = letters.size();
        long[] coef = new long[n];
        long[] size = new long[n];
        boolean[] leading = new boolean[n];
        for (int i = 0; i < n; i++) {
            coef[i] = weight.get(letters.get(i));
            size[i] = Math.abs(coef[i]);
            leading[i] = leadingLetters.contains(letters.get(i));
        }
        long[] bound = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) bound[i] = bound[i + 1] + 9 * size[i];
        return assignFrom(0, 0, coef, bound, leading, new boolean[10]);
    }

    private static boolean assignFrom(int i, long total, long[] coef, long[] bound, boolean[] leading, boolean[] used) {
        long reach = bound[i];
        if (i == coef.length) return total == 0;
        if (Math.abs(total) > reach) return false;
        for (int digit = 0; digit < 10; digit++) {
            if (used[digit] || (digit == 0 && leading[i])) continue;
            used[digit] = true;
            long add = coef[i] * digit;
            if (assignFrom(i + 1, total + add, coef, bound, leading, used)) return true;
            used[digit] = false;
        }
        return false;
    }
}
