class Solution {
    public String smallestAfterColorSwaps(String s, String colors) {
        char[] letters = s.toCharArray();
        int n = letters.length;
        char[] colour = new char[n];
        for (int i = 0; i < n; i++) colour[i] = colors.charAt(letters[i] - 'a');
        for (int place = 0; place < n; place++) {
            // The first letter after this place with a different colour.
            int other = place + 1;
            while (other < n && colour[other] == colour[place]) other++;
            int pick = place;
            if (other < n && letters[other] < letters[place]) pick = other;
            // Every letter it passes has the other colour, so each swap is allowed.
            for (int at = pick; at > place; at--) {
                swap(letters, at);
                swap(colour, at);
            }
        }
        return new String(letters);
    }

    private void swap(char[] row, int at) {
        char left = row[at - 1];
        row[at - 1] = row[at];
        row[at] = left;
    }
}
