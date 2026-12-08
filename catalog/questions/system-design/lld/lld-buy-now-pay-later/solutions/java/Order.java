class Order {
    final String id;
    final String user;
    final long total;
    final long due;
    long balance;
    long paid = 0;
    boolean defaulted = false;

    Order(String id, String user, long total, long due) {
        this.id = id;
        this.user = user;
        this.total = total;
        this.due = due;
        this.balance = total;
    }

    long pay(long amount) {
        long applied = Math.min(amount, balance);
        balance -= applied;
        paid += applied;
        return applied;
    }

    String status() {
        if (balance == 0) return "paid";
        if (defaulted) return "overdue";
        return paid > 0 ? "partial" : "unpaid";
    }
}
