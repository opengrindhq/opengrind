class Solution {
    public List<String> allSubstrings(String s) {
        List<String> result = new ArrayList<>();
        for (int start = 0; start < s.length(); start++)
            for (int end = start + 1; end <= s.length(); end++) { // end is the position just after the last letter
                String substring = s.substring(start, end);
                result.add(substring);
            }
        return result;
    }
}
