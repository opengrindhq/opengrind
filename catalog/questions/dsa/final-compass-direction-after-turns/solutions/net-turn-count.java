class Solution {
    public String finalDirection(String moves) {
        String names = "NESW";
        int d = 0;
        for (char c : moves.toCharArray()) {
            if (c == 'R') d++;
            else d--;
        }
        return String.valueOf(names.charAt(((d % 4) + 4) % 4));
    }
}
