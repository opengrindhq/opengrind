class Checking implements AccountKind {
    public boolean takesLimit() {
        return true;
    }

    public long lowest(Account account) {
        return -account.limit;
    }

    public String closePeriod(Account account, Terms terms) {
        long fee = terms.feeCents;
        if (fee > 0 && account.balance - fee >= lowest(account)) {
            account.balance -= fee;
            return "fee " + fee;
        }
        return null;
    }
}
