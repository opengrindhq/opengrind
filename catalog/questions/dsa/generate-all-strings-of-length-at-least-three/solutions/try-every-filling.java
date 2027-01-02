class Solution {
    public List<String> allStrings(char[] chars) {
        List<String> result = new ArrayList<>();
        List<String> strings = new ArrayList<>();
        strings.add("");
        for (int size = 1; size <= chars.length; size++) {
            List<String> grown = new ArrayList<>();
            for (String string : strings) {
                for (char c : chars) {
                    String longer = string + c;
                    grown.add(longer);
                    if (size >= 3 && allDifferent(longer)) result.add(longer);
                }
            }
            strings = grown;
        }
        return result;
    }

    private boolean allDifferent(String s) {
        boolean[] seen = new boolean[128];
        for (int i = 0; i < s.length(); i++) {
            if (seen[s.charAt(i)]) return false;
            seen[s.charAt(i)] = true;
        }
        return true;
    }
}
