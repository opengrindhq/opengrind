class Solution {
    public String convertToTitle(int columnNumber) {
        StringBuilder letters = new StringBuilder();
        int n = columnNumber;
        while (n > 0) {
            int earlier = n - 1;       // the columns before column n
            int rows = earlier / 26;   // full rows of 26 among them
            int place = earlier % 26;  // where column n sits in its own row, 0 to 25
            char letter = (char) ('A' + place);
            letters.append(letter);
            n = rows;  // the letters in front are the name of this column
        }
        return letters.reverse().toString();
    }
}
