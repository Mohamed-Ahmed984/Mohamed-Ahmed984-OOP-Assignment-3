# Part 03

## BlockedUsers
For B blocked IDs and R requests, the list cost O(B × R) in the worst case. It took 27 ms. Building one HashSet inside CountBlocked and reusing it costs O(B + R) on average and O(B) extra space. It took 2 ms including construction. Both runs found 5,000 matches for 5,000 requests against 50,000 IDs.

## Students
The old method built a million students before the first iteration. GetAllStudents now returns IEnumerable<Student> with yield return. The caller stops at 3, so only 3 students are created.
