class Solution {
    public int[] sequentialDigits(int low, int high) {
        List<Integer> found = new ArrayList<>();
        // Lengths and first digits both go up, so the candidates come out in increasing order.
        for (int length = 1; length <= 9; length++) {
            for (int first = 1; first + length - 1 <= 9; first++) {
                int number = 0;
                for (int digit = first; digit < first + length; digit++) {
                    number = number * 10 + digit;
                }
                if (number >= low && number <= high) {
                    found.add(number);
                }
            }
        }
        int[] result = new int[found.size()];
        for (int i = 0; i < found.size(); i++) {
            result[i] = found.get(i);
        }
        return result;
    }
}
