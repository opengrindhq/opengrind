class Solution {
    public int[] deckRevealedIncreasing(int[] deck) {
        int n = deck.length;
        int[] sortedDeck = deck.clone();
        Arrays.sort(sortedDeck);
        // The queue holds the positions in the order the reveal routine reaches them.
        ArrayDeque<Integer> order = new ArrayDeque<>();
        for (int i = 0; i < n; i++) order.addLast(i);
        int[] answer = new int[n];
        for (int value : sortedDeck) {
            answer[order.pollFirst()] = value;
            if (!order.isEmpty()) order.addLast(order.pollFirst());
        }
        return answer;
    }
}
