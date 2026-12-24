class SeatManager {
    /**
     * @param {number} n
     */
    constructor(n) {
        this.taken = new Array(n + 1).fill(false);  // one flag per seat, indexed by seat number
    }

    /**
     * @return {number}
     */
    reserve() {
        let seat = 1;
        while (this.taken[seat]) {
            seat++;
        }
        this.taken[seat] = true;
        return seat;
    }

    /**
     * @param {number} seatNumber
     * @return {void}
     */
    unreserve(seatNumber) {
        this.taken[seatNumber] = false;
    }
}
