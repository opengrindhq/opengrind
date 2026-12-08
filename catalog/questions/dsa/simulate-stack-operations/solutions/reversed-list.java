class Solution {
    public List<Integer> simulateStackOperations(int[] elements, String[] operations) {
        ArrayList<Integer> stack = new ArrayList<>();
        for (int i = elements.length - 1; i >= 0; i--) {
            stack.add(elements[i]);
        }
        List<Integer> popped = new ArrayList<>();
        for (String op : operations) {
            if (op.equals("pop")) {
                popped.add(stack.remove(stack.size() - 1));
            } else if (op.startsWith("push ")) {
                stack.add(Integer.parseInt(op.substring(5)));
            }
        }
        return popped;
    }
}
