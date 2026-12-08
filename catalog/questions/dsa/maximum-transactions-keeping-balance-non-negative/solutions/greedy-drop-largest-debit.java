class Solution {
    public int maxTransactions(int[] amounts) {
        PriorityQueue<Integer> debits = new PriorityQueue<>();
        long balance = 0;
        int kept = 0;
        for (int amount : amounts) {
            balance += amount;
            kept++;
            if (amount < 0) debits.add(amount);
            if (balance < 0) {
                balance -= debits.poll();
                kept--;
            }
        }
        return kept;
    }
}
