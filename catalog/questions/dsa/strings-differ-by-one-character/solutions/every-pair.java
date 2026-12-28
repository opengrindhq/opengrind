class Solution {
    public boolean hasOneCharDifference(String[] strings) {
        List<String> unique = new ArrayList<>(new LinkedHashSet<>(Arrays.asList(strings)));
        for (int a = 0; a < unique.size(); a++) {
            for (int b = a + 1; b < unique.size(); b++) {
                String first = unique.get(a), second = unique.get(b);
                int differences = 0;
                for (int i = 0; i < first.length(); i++) {
                    if (first.charAt(i) != second.charAt(i)) differences++;
                }
                if (differences == 1) return true;
            }
        }
        return false;
    }
}
