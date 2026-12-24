class Solution {
    public List<List<Integer>> palindromePairs(String[] words) {
        Map<String, Integer> index = new HashMap<>();
        for (int i = 0; i < words.length; i++) {
            index.put(words[i], i);
        }
        Set<Long> found = new HashSet<>();
        for (int i = 0; i < words.length; i++) {
            String w = words[i];
            for (int p = 0; p <= w.length(); p++) {
                String left = w.substring(0, p), right = w.substring(p);
                String leftBack = reverse(left), rightBack = reverse(right);
                Integer after = right.equals(rightBack) ? index.get(leftBack) : null;
                if (after != null && after != i) {
                    found.add((long) i * 100000 + after);
                }
                Integer before = left.equals(leftBack) ? index.get(rightBack) : null;
                if (before != null && before != i) {
                    found.add((long) before * 100000 + i);
                }
            }
        }
        List<List<Integer>> out = new ArrayList<>();
        for (long code : found) {
            out.add(Arrays.asList((int) (code / 100000), (int) (code % 100000)));
        }
        return out;
    }

    private static String reverse(String t) {
        return new StringBuilder(t).reverse().toString();
    }
}
