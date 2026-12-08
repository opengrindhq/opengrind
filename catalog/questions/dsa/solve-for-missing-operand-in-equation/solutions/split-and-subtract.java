class Solution {
    public int[] solveMissing(String[] equations) {
        int[] answers = new int[equations.length];
        for (int i = 0; i < equations.length; i++) {
            String[] sides = equations[i].split("=");
            String[] terms = sides[0].split("\\+");
            int total = Integer.parseInt(sides[1]);
            if (terms[0].equals("x")) {
                answers[i] = total - Integer.parseInt(terms[1]);
            } else {
                answers[i] = total - Integer.parseInt(terms[0]);
            }
        }
        return answers;
    }
}
