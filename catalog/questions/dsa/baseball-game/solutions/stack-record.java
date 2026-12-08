class Solution {
    public int calPoints(String[] operations) {
        int[] scores = new int[operations.length];
        int top = 0;
        for (String op : operations) {
            if (op.equals("C")) {
                top--;
            } else if (op.equals("D")) {
                scores[top] = 2 * scores[top - 1];
                top++;
            } else if (op.equals("+")) {
                scores[top] = scores[top - 1] + scores[top - 2];
                top++;
            } else {
                scores[top] = Integer.parseInt(op);
                top++;
            }
        }
        int total = 0;
        for (int i = 0; i < top; i++) total += scores[i];
        return total;
    }
}
