class Solution {
    private void splitAndSort(String s, List<Character> low, List<Character> up) {
        for (char c : s.toCharArray()) {
            if (c >= 'a' && c <= 'z') low.add(c);
            else up.add(c);
        }
        Collections.sort(low);
        Collections.sort(up);
    }

    public String sortAlternating(String s) {
        List<Character> lower = new ArrayList<>();
        List<Character> upper = new ArrayList<>();
        splitAndSort(s, lower, upper);

        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < lower.size() && i < upper.size()) {
            out.append(lower.get(i));
            out.append(upper.get(i));
            i++;
        }
        // At most one of these two loops runs: one list is already used up.
        while (i < lower.size()) out.append(lower.get(i++));
        while (i < upper.size()) out.append(upper.get(i++));
        return out.toString();
    }
}
