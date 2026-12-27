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
      const value = this.values[i];
      const held = this.notes[i];
      const fit = Math.floor(due / value);  // how many notes of this value the amount still owed has room for
      const use = Math.min(held, fit);
      taken[i] = use;
      due -= use * value;
    }
    if (due > 0) return [-1];
    for (let j = 0; j < 5; j++) this.notes[j] -= taken[j];
    return taken;
  }
}
