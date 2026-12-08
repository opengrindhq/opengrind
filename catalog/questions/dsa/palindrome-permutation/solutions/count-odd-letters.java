class Solution {
    public boolean canFormPalindrome(String s) {
        Set<Character> unpaired = new HashSet<>();
        for (char ch : s.toCharArray()) {
            if (!unpaired.remove(ch)) {
                unpaired.add(ch);
            }
        }
        return unpaired.size() <= 1;
    }
}
