class Solution {
    public List<String> duplicateCharacters(String s) {
        List<String> result = new ArrayList<>();
        int n = s.length();
        for (int i = 0; i < n; i++) {
            int count = 0;
            boolean first = true;
            for (int j = 0; j < n; j++) {
                if (s.charAt(j) == s.charAt(i)) {
                    count++;
                    if (j < i) first = false;
                }
            }
            if (first && count > 1) result.add(s.charAt(i) + " " + count);
        }
        return result;
    }
}
