class Solution {
    public int runningBalance(int[] transactions, int index) {
        int balance = 0;
        for (int i = 0; i <= index; i++) {
            balance += transactions[i];
        }
        return balance;
    }
}
