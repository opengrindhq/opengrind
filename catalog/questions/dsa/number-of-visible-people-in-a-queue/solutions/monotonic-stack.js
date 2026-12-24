function canSeePersonsCount(heights) {
  const n = heights.length;
  const answer = new Array(n).fill(0);
  const stack = []; // heights that can still be seen from further left; the shortest is on top
  for (let i = n - 1; i >= 0; i--) {
    const height = heights[i];
    let seen = 0;
    while (stack.length > 0 && stack[stack.length - 1] < height) {
      stack.pop(); // seen from here, and hidden behind this person from now on
      seen++;
    }
    if (stack.length > 0) seen++; // the first taller person is seen too, and hides everyone after them
    answer[i] = seen;
    stack.push(height);
  }
  return answer;
}
