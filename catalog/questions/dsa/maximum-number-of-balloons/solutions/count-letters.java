class Solution {
    public int maxNumberOfBalloons(String text) {
        int[] counts = new int[26];
        for (int i = 0; i < text.length(); i++) {
            char letter = text.charAt(i);
            counts[letter - 'a']++;
        }

        char[] letters = {'b', 'a', 'l', 'o', 'n'};
        int[] perCopy = {1, 1, 2, 2, 1};
        int copies = text.length(); // more than enough: every letter below can only lower it
        for (int i = 0; i < letters.length; i++) {
            char wanted = letters[i];
            int needed = perCopy[i];
            int have = counts[wanted - 'a'];
            int limit = have / needed; // the copies this one letter is enough for
            copies = Math.min(copies, limit);
        }
        return copies;
    }
}
