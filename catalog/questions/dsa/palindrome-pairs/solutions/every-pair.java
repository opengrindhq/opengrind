class Solution {
    public List<List<Integer>> palindromePairs(String[] words) {
        List<List<Integer>> out = new ArrayList<>();
        for (int i = 0; i < words.length; i++) {
            for (int j = 0; j < words.length; j++) {
                if (i != j) {
                    String joined = words[i] + words[j];
                    if (joined.equals(new StringBuilder(joined).reverse().toString())) {
                        out.add(Arrays.asList(i, j));
                    }
                }
            }
        }
        return out;
    }
}
