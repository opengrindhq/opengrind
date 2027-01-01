class Solution {
    public int commonDigit(int a, int b, int c) {
        Set<Integer> shared = new HashSet<>(); // before reading anything, any digit could be the one
        for (int digit = 0; digit <= 9; digit++) shared.add(digit);
        for (int number : new int[] {a, b, c}) {
            Set<Integer> digits = new HashSet<>();
            for (char ch : String.valueOf(number).toCharArray()) digits.add(ch - '0');
            shared.retainAll(digits); // drop every digit this number lacks
        }
        if (shared.isEmpty()) return -1;
        return shared.iterator().next();
    }
}
