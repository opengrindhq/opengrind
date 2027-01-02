class Solution {
    public int generateKey(int num1, int num2, int num3) {
        String[] padded = {
            String.format("%04d", num1),
            String.format("%04d", num2),
            String.format("%04d", num3)
        };
        StringBuilder key = new StringBuilder();
        for (int column = 0; column < 4; column++) {
            char smallest = '9';
            for (String text : padded) {
                if (text.charAt(column) < smallest) smallest = text.charAt(column);
            }
            key.append(smallest);
        }
        // Reading the text as an integer drops the zeros at its front.
        return Integer.parseInt(key.toString());
    }
}
