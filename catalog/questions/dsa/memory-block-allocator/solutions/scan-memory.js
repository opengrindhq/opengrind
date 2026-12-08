class Allocator {
  constructor(n) {
    this.owner = new Array(n).fill(0);  // 0 means the unit is free
  }

  allocate(size, mId) {
    let run = 0;
    for (let i = 0; i < this.owner.length; i++) {
      run = this.owner[i] === 0 ? run + 1 : 0;
      if (run === size) {
        const start = i - size + 1;
        for (let j = start; j <= i; j++) this.owner[j] = mId;
        return start;
      }
    }
    return -1;
  }

  freeMemory(mId) {
    let freed = 0;
    for (let i = 0; i < this.owner.length; i++)
      if (this.owner[i] === mId) {
        this.owner[i] = 0;
        freed++;
      }
    return freed;
  }
}
