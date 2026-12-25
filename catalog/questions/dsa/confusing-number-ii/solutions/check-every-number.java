class Solution {
    public int countConfusingNumbers(int n) {
        Map<Character, Character> rotate = Map.of('0', '0', '1', '1', '6', '9', '8', '8', '9', '6');
        int count = 0;
        for (int x = 1; x <= n; x++) {
            String text = Integer.toString(x);
            boolean canTurn = true;
            for (char c : text.toCharArray()) {
                if (!rotate.containsKey(c)) canTurn = false;
            }
            if (canTurn) {
                StringBuilder turnedText = new StringBuilder();
                for (int i = text.length() - 1; i >= 0; i--) turnedText.append(rotate.get(text.charAt(i)));
                long turned = Long.parseLong(turnedText.toString());
                if (turned != x) count++;
            }
        }
        return count;
    }
}
