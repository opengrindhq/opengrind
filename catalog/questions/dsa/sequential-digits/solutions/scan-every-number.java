class Solution {
    public int[] sequentialDigits(int low, int high) {
        List<Integer> found = new ArrayList<>();
        for (int number = low; number <= high; number++) {
            String digits = Integer.toString(number);
            boolean sequential = true;
            for (int i = 0; i + 1 < digits.length(); i++) {
                if (digits.charAt(i + 1) != digits.charAt(i) + 1) {
                    sequential = false;
                    break;
                }
            }
            if (sequential) {
                found.add(number);
            }
        }
        int[] result = new int[found.size()];
        for (int i = 0; i < found.size(); i++) {
            result[i] = found.get(i);
        }
        return result;
    }
}
