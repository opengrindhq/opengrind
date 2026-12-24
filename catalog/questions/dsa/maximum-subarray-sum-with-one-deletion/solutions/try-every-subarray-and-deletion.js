function maximumSum(arr) {
  const n = arr.length;
  let best = arr[0];
  for (let left = 0; left < n; left++) {
    for (let right = left; right < n; right++) {
      let total = 0;
      for (let i = left; i <= right; i++) total += arr[i];
      let most = total; // the most this part can leave, with or without a deletion
      let gone = -1; // the place of the value deleted to get there, or -1 for none
      if (right > left) {
        // Delete each value in turn; two or more values leave at least one behind.
        for (let drop = left; drop <= right; drop++) {
          if (total - arr[drop] > most) {
            most = total - arr[drop];
            gone = drop;
          }
        }
      }
      best = Math.max(best, most);
    }
  }
  return best;
}
