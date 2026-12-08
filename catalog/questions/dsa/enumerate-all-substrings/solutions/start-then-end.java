class Solution {
    public List<String> allSubstrings(String s) {
        List<String> result = new ArrayList<>();
        for (int start = 0; start < s.length(); start++)
            for (int end = start + 1; end <= s.length(); end++)
                result.add(s.substring(start, end));
        return result;
    }
}
