class Bank {
    /**
     * @param {number[]} balance
     */
    constructor(balance) {
        this.balance = balance.slice();
    }

    exists(account) {
        return account >= 1 && account <= this.balance.length;
    }

    /**
     * @param {number} account1
     * @param {number} account2
     * @param {number} money
     * @return {boolean}
     */
    transfer(account1, account2, money) {
        if (!this.exists(account1) || !this.exists(account2) || this.balance[account1 - 1] < money) return false;
        this.balance[account1 - 1] -= money;
        this.balance[account2 - 1] += money;
        return true;
    }

    deposit(account, money) {
        if (!this.exists(account)) return false;
        this.balance[account - 1] += money;
        return true;
    }

    withdraw(account, money) {
        if (!this.exists(account) || this.balance[account - 1] < money) return false;
        this.balance[account - 1] -= money;
        return true;
    }
}
