class Solution {
    public String interpret(String command) {
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < command.length()) {
            if (command.charAt(i) == 'G') {
                out.append('G');
                i += 1;
            } else if (command.charAt(i + 1) == ')') {
                out.append('o');
                i += 2;
            } else {
                out.append("al");
                i += 4;
            }
        }
        return out.toString();
    }
}
