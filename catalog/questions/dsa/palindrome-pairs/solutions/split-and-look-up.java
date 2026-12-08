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
                String left = w.substring(0, p);
                String right = w.substring(p);
                if (isPalin(right)) {
                    Integer j = index.get(reverse(left));
                    if (j != null && j != i) {
                        found.add((long) i * 100000 + j);
                    }
                }
                if (isPalin(left)) {
                    Integer j = index.get(reverse(right));
                    if (j != null && j != i) {
                        found.add((long) j * 100000 + i);
                    }
                }
            }
        }
        List<List<Integer>> out = new ArrayList<>();
        for (long code : found) {
            out.add(Arrays.asList((int) (code / 100000), (int) (code % 100000)));
        }
        return out;
    }

    private static boolean isPalin(String t) {
        return reverse(t).equals(t);
    }

    private static String reverse(String t) {
        return new StringBuilder(t).reverse().toString();
    }
}
