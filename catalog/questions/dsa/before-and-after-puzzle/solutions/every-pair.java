class Solution {
    public List<String> beforeAndAfter(String[] phrases) {
        int n = phrases.length;
        String[][] words = new String[n][];
        for (int i = 0; i < n; i++) {
            words[i] = phrases[i].split(" ");
        }
        TreeSet<String> merged = new TreeSet<>();
        for (int i = 0; i < n; i++) {
            String last = words[i][words[i].length - 1];
            for (int j = 0; j < n; j++) {
                if (j != i && words[j][0].equals(last)) {
                    List<String> parts = new ArrayList<>(Arrays.asList(words[i]));
                    parts.addAll(Arrays.asList(words[j]).subList(1, words[j].length));
                    merged.add(String.join(" ", parts));
                }
            }
        }
        return new ArrayList<>(merged);
    }
}
