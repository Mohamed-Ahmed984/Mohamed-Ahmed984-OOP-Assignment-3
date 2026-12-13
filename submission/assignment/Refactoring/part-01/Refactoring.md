# Part 01

## ShippingCostCalculator
A switch forced a calculator edit for each carrier. Each carrier now implements ICarrier and owns its rate.

## OrderProcessor
Process constructed SQL and SMTP objects. Constructor injection lets the caller supply any repository and sender implementing the two interfaces.

## Notifications
Each channel duplicated urgent and scheduled subclasses. A notification now combines a channel with two independent options. Scheduling prints the time as in the starter.

## Proof
- Carrier file: src/UPS.cs (sample rate of 16 per kg).
- Channel file: src/PushChannel.cs.
- Existing classes left unchanged when adding these two extensions: yes. Only Program.cs wires them in.
