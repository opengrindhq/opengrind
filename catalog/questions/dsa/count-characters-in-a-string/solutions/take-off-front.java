class Solution {
    public int countCharacters(String s) {
        String rest = s;
        int count = 0;
        while (!rest.equals("")) {
            rest = rest.substring(1);  // a new string, without the first character
            count++;
        }
        return count;
    }
}
