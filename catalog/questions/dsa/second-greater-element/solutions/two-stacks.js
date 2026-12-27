/**
 * @param {number[]} nums
 * @return {number[]}
 */
function secondGreaterElement(nums) {
    const answer = new Array(nums.length).fill(-1);
    const waitingFirst = [];
    const waitingSecond = [];
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        while (waitingSecond.length && nums[waitingSecond[waitingSecond.length - 1]] < x) {
            const j = waitingSecond.pop();
            answer[j] = x;
        }
        const moved = [];
        while (waitingFirst.length && nums[waitingFirst[waitingFirst.length - 1]] < x) {
            moved.push(waitingFirst.pop());
        }
        for (let k = moved.length - 1; k >= 0; k--) {
            waitingSecond.push(moved[k]);
        }
        waitingFirst.push(i);
    }
    return answer;
}
