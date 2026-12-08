function minimumChairs(s) {
  let occupied = 0;
  let most = 0;
  for (const event of s) {
    if (event === "E") {
      occupied++;
      most = Math.max(most, occupied);
    } else {
      occupied--;
    }
  }
  return most;
}
