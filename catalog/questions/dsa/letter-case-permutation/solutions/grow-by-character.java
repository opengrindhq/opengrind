class Solution {
    public List<String> letterCasePermutation(String s) {
        List<String> results = new ArrayList<>();
        results.add("");
        for (char ch : s.toCharArray()) {
            List<String> next = new ArrayList<>();
            for (String r : results) {
                if (Character.isLetter(ch)) {
                    next.add(r + Character.toLowerCase(ch));
                    next.add(r + Character.toUpperCase(ch));
                } else {
                    next.add(r + ch);
                }
            }
            results = next;
        }
        return results;
    }
}
