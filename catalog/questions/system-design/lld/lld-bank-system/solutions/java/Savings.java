class Savings implements AccountKind {
    public boolean takesLimit() {
        return false;
    }

    public long lowest(Account account) {
        return 0;
    }

    public String closePeriod(Account account, Terms terms) {
        long interest = account.balance > 0 ? account.balance * terms.interestBp / 10000 : 0;
        if (interest > 0) {
            account.balance += interest;
            return "interest " + interest;
        }
        return null;
    }
}
