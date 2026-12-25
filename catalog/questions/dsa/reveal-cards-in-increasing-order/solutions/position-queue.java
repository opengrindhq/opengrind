class Solution {
    public int[] deckRevealedIncreasing(int[] deck) {
        int n = deck.length;
        int[] sortedDeck = deck.clone();
        Arrays.sort(sortedDeck);
        // The queue holds the positions still in the deck, top first.
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        for (int i = 0; i < n; i++) queue.addLast(i);
        int[] answer = new int[n];
        for (int value : sortedDeck) {
            int position = queue.pollFirst();
            answer[position] = value;
            if (!queue.isEmpty()) queue.addLast(queue.pollFirst());
        }
        return answer;
    }
}
