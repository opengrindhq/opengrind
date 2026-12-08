class ATM {
  constructor() {
    this.values = [20, 50, 100, 200, 500];
    this.notes = [0, 0, 0, 0, 0];  // notes held of each value
  }

  /**
   * @param {number[]} banknotesCount
   * @return {void}
   */
  deposit(banknotesCount) {
    for (let i = 0; i < 5; i++) this.notes[i] += banknotesCount[i];
  }

  /**
   * @param {number} amount
   * @return {number[]}
   */
  withdraw(amount) {
    const taken = [0, 0, 0, 0, 0];
    let due = amount;
    for (let i = 4; i >= 0; i--) {
      const use = Math.min(this.notes[i], Math.floor(due / this.values[i]));
      taken[i] = use;
      due -= use * this.values[i];
    }
    if (due > 0) return [-1];
    for (let i = 0; i < 5; i++) this.notes[i] -= taken[i];
    return taken;
  }
}
