class Solution {
    public int firstSharedIndex(String a, String b) {
        Set<Character> bLetters = new HashSet<>();
        for (int j = 0; j < b.length(); j++) {
            char letter = b.charAt(j);
            bLetters.add(letter);
        }
        for (int i = 0; i < a.length(); i++) {
            char ch = a.charAt(i);
            boolean shared = bLetters.contains(ch);
            if (shared) return i;
        }
        return -1;
    }
}
