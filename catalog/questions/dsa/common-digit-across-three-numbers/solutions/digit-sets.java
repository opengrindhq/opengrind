class Solution {
    public int commonDigit(int a, int b, int c) {
        Set<Integer> kept = new HashSet<>(); // before reading anything, any digit could be the one
        for (int digit = 0; digit <= 9; digit++) kept.add(digit);
        for (int number : new int[] {a, b, c}) {
            Set<Integer> digits = new HashSet<>();
            for (char ch : String.valueOf(number).toCharArray()) digits.add(ch - '0');
            kept.retainAll(digits); // drop every digit this number lacks
        }
        int answer = kept.isEmpty() ? -1 : kept.iterator().next(); // the one digit left, or -1 if none is
        return answer;
    }
}
