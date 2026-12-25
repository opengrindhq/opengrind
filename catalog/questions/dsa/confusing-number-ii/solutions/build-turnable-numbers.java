class Solution {
    public int countConfusingNumbers(int n) {
        Map<Character, Character> rotate = Map.of('0', '0', '1', '1', '6', '9', '8', '8', '9', '6');
        int count = 0;
        Deque<Long> pending = new ArrayDeque<>();
        for (long x : new long[]{1, 6, 8, 9}) {
            if (x <= n) pending.push(x);
        }
        while (!pending.isEmpty()) {
            long x = pending.pop();
            String text = Long.toString(x);
            StringBuilder turnedText = new StringBuilder();
            for (int i = text.length() - 1; i >= 0; i--) turnedText.append(rotate.get(text.charAt(i)));
            long turned = Long.parseLong(turnedText.toString());
            if (turned != x) count++;
            for (int d : new int[]{0, 1, 6, 8, 9}) {
                if (x * 10 + d <= n) pending.push(x * 10 + d);
            }
        }
        return count;
    }
}
